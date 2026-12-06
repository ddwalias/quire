// btkThrAttrs members of asyncoremt.dll: the stack address, the attribute word and the name buffer are read in place.

enum BtkErrorT {};
enum PriorityT {};

class btkThrAttrs {
public:
    btkThrAttrs();
    bool operator!() const;
    explicit operator bool() const;
    bool IsDetached() const;
    const char* GetName() const;
    unsigned __int64 GetStackSize() const;
    PriorityT GetInitialPriority() const;
private:
    void* stackAddress;
    char name[0x40];
    unsigned int attributes;
};

btkThrAttrs::btkThrAttrs() : stackAddress(nullptr), attributes(1)
{
    name[0] = '\0';
}

bool btkThrAttrs::operator!() const
{
    return !(attributes & 1);
}

btkThrAttrs::operator bool() const
{
    return attributes & 1;
}

bool btkThrAttrs::IsDetached() const
{
    return (attributes >> 1) & 1;
}

const char* btkThrAttrs::GetName() const
{
    return name;
}

unsigned __int64 btkThrAttrs::GetStackSize() const
{
    return (static_cast<unsigned __int64>(attributes) >> 6) & 0x1FFFFFF;
}

PriorityT btkThrAttrs::GetInitialPriority() const
{
    return static_cast<PriorityT>(static_cast<int>(attributes << 26) >> 28);
}
