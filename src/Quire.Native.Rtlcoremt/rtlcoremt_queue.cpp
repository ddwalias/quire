#include <string.h>


// Queue nodes and list heads of rtlcoremt.dll. A node keeps its link in the first word; the two data words
// follow it. The single-producer list head is the first word of its object.

struct btkLQNode {
    btkLQNode(void const* first, void const* second);
    btkLQNode& operator=(btkLQNode const& other);
    btkLQNode& operator=(btkLQNode&& other);

    btkLQNode* next;
    void const* first;
    void const* second;
};

extern "C" void btkMbRead(void);
extern "C" void btkMbWrite(void);

class btkSPSCQueue {
public:
    class ListT {
    public:
        void PushBackNode(btkLQNode* node);
        void AppendNode(btkLQNode* node);
        btkLQNode* ExtractNode(void** first, void** second);
        bool IsEmpty();
        ListT& operator=(ListT const& other);

    private:
        void Scan();

        btkLQNode* head;
        btkLQNode* cursor;
        // Members between the cursor and the tail are not used by the functions implemented so far.
        unsigned char unused[0x40 - 2 * sizeof(btkLQNode*)];
        btkLQNode* tail;
    };

    void PushNode(btkLQNode* node);

private:
    // The producer list sits behind 0x80 bytes of queue state that are not mirrored yet.
    unsigned char unmirrored[0x80];
    ListT producer;
};

class btkMPMCQueue {
public:
    struct LLSCVarT {
    public:
        LLSCVarT();
        LLSCVarT& operator=(LLSCVarT const& other);
        LLSCVarT& operator=(LLSCVarT&& other);

    private:
        void* first;
        void* second;
        void* third;
    };

    // Node of the multi-producer queue: five words. The copy moves the whole node as one block.
    struct NodeT {
        NodeT(void const* first, void const* second);
        NodeT(void const* first, void const* second, NodeT* link, long long tag);
        NodeT& operator=(NodeT&& other);
        NodeT& operator=(NodeT const& other);

        NodeT* next;
        void const* first;
        void const* second;
        NodeT* link;
        long long tag;
    };
};

class btkLLSCVar {
public:
    btkLLSCVar& operator=(btkLLSCVar const& other);

private:
    void* first;
    void* second;
    double third;
};

class btkRefCountable {
public:
    virtual void Retain() const;
    virtual void Release() const;
    btkRefCountable& operator=(btkRefCountable const& other);

private:
    virtual void Free();
    int refCount;
};

struct BtkRefCountableDeleteDispatch {
    virtual void Reserved0();
    virtual void Reserved1();
    virtual void Delete(unsigned int flags);
};

struct BtkRefCountableFreeDispatch {
    virtual void Reserved0();
    virtual void Reserved1();
    virtual void Reserved2();
    virtual void Free();
};

extern "C" long mem_helper_246E0(long volatile* value);

class btkCbStack {
public:
    btkCbStack();
    void Clear();

private:
    int count;
    int reserved;
    void* last;
};

btkLQNode::btkLQNode(void const* first, void const* second)
    : next(nullptr), first(first), second(second)
{
}

// The copy moves the whole extent as one block, as the original does.
btkLQNode& btkLQNode::operator=(btkLQNode const& other)
{
    memcpy(this, &other, sizeof(*this));
    return *this;
}

btkLQNode& btkLQNode::operator=(btkLQNode&& other)
{
    next = other.next;
    first = other.first;
    second = other.second;
    return *this;
}

btkMPMCQueue::LLSCVarT& btkMPMCQueue::LLSCVarT::operator=(LLSCVarT&& other)
{
    first = other.first;
    second = other.second;
    third = other.third;
    return *this;
}

btkMPMCQueue::LLSCVarT& btkMPMCQueue::LLSCVarT::operator=(LLSCVarT const& other)
{
    memcpy(this, &other, sizeof(*this));
    return *this;
}

btkSPSCQueue::ListT& btkSPSCQueue::ListT::operator=(ListT const& other)
{
    memcpy(this, &other, sizeof(*this));
    return *this;
}

btkLLSCVar& btkLLSCVar::operator=(btkLLSCVar const& other)
{
    memcpy(this, &other, sizeof(*this));
    return *this;
}

btkRefCountable& btkRefCountable::operator=(btkRefCountable const& other)
{
    refCount = other.refCount;
    return *this;
}

void btkRefCountable::Release() const
{
    if (mem_helper_246E0(reinterpret_cast<long volatile*>(const_cast<int*>(&refCount))) == 0) {
        reinterpret_cast<BtkRefCountableFreeDispatch*>(const_cast<btkRefCountable*>(this))->Free();
    }
}

void btkRefCountable::Free()
{
    if (this != nullptr) {
        reinterpret_cast<BtkRefCountableDeleteDispatch*>(this)->Delete(1);
    }
}

void btkSPSCQueue::ListT::PushBackNode(btkLQNode* node)
{
    node->next = head;
    head = node;
}

void btkSPSCQueue::PushNode(btkLQNode* node)
{
    producer.AppendNode(node);
}

void btkSPSCQueue::ListT::Scan()
{
    if (cursor->next != nullptr) {
        cursor = cursor->next;
        btkMbRead();
    }
}

void btkSPSCQueue::ListT::AppendNode(btkLQNode* node)
{
    node->next = nullptr;
    btkMbWrite();
    tail->next = node;
    tail = node;
}

btkLQNode* btkSPSCQueue::ListT::ExtractNode(void** first, void** second)
{
    btkLQNode* node = head;
    head = node->next;
    if (first != nullptr) {
        *first = const_cast<void*>(head->first);
    }
    if (second != nullptr) {
        *second = const_cast<void*>(head->second);
    }
    return node;
}

bool btkSPSCQueue::ListT::IsEmpty()
{
    if (head == cursor && cursor->next != nullptr) {
        cursor = cursor->next;
        btkMbRead();
    }
    return head == cursor;
}

btkMPMCQueue::NodeT::NodeT(void const* first, void const* second)
    : next(nullptr), first(first), second(second), link(nullptr), tag(0x200000000)
{
}

btkMPMCQueue::NodeT::NodeT(void const* first, void const* second, NodeT* link, long long tag)
    : next(nullptr), first(first), second(second), link(link), tag(tag)
{
}

btkMPMCQueue::NodeT& btkMPMCQueue::NodeT::operator=(NodeT&& other)
{
    next = other.next;
    first = other.first;
    second = other.second;
    link = other.link;
    tag = other.tag;
    return *this;
}

btkMPMCQueue::NodeT& btkMPMCQueue::NodeT::operator=(NodeT const& other)
{
    memcpy(this, &other, sizeof(*this));
    return *this;
}

btkMPMCQueue::LLSCVarT::LLSCVarT()
    : first(nullptr), second(nullptr), third(nullptr)
{
}

btkCbStack::btkCbStack()
    : count(0), reserved(0), last(nullptr)
{
}

void btkCbStack::Clear()
{
    count = 0;
}


