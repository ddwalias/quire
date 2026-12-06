// EvNotifyT accessors of asyncoremt.dll: they return addresses of the opaque base and payload inside the structure.

struct EvNotifyHeader {
    char bytes[0x50];
};

struct EvNotifyT {
    EvNotifyT& operator=(EvNotifyT const&);
private:
    unsigned __int64 GetOpaqueBase() const;
public:
    void* GetOpaquePayload() const;
private:
    EvNotifyHeader header;
};

EvNotifyT& EvNotifyT::operator=(EvNotifyT const&) = default;

unsigned __int64 EvNotifyT::GetOpaqueBase() const
{
    return reinterpret_cast<unsigned __int64>(this) + 0x50;
}

void* EvNotifyT::GetOpaquePayload() const
{
    return reinterpret_cast<char*>(const_cast<EvNotifyT*>(this)) + 0x68;
}
