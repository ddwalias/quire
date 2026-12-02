#include <string.h>

// Queue nodes and list heads of rtlcoremt.dll. A node keeps its link in the first word; the two data words
// follow it. The single-producer list head is the first word of its object.

struct btkLQNode {
    btkLQNode(void const* first, void const* second);
    btkLQNode& operator=(btkLQNode const& other);

    btkLQNode* next;
    void const* first;
    void const* second;
};

class btkSPSCQueue {
public:
    class ListT {
    public:
        void PushBackNode(btkLQNode* node);
        ListT& operator=(ListT const& other);

    private:
        btkLQNode* head;
        // Extent of the list head is 0x48 bytes (copy-assignment size); the members behind head are not used yet.
        unsigned char unused[0x48 - sizeof(btkLQNode*)];
    };
};

class btkMPMCQueue {
public:
    class LLSCVarT {
    public:
        LLSCVarT();

    private:
        void* first;
        void* second;
        void* third;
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
    btkRefCountable& operator=(btkRefCountable const& other);

private:
    int refCount;
};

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

void btkSPSCQueue::ListT::PushBackNode(btkLQNode* node)
{
    node->next = head;
    head = node;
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
