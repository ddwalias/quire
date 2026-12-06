// btkThrAttrs accessors of asyncoremt.dll: the attribute word and the name buffer are read in place.

enum PriorityT {};

class btkThrAttrs {
public:
    bool operator!() const;
    explicit operator bool() const;
    bool IsDetached() const;
    const char* GetName() const;
    unsigned __int64 GetStackSize() const;
    PriorityT GetInitialPriority() const;
private:
    char reserved[0x8];
    char name[0x40];
    unsigned int attributes;
};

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
