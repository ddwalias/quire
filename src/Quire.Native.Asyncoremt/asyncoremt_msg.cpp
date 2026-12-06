// btkMsgEnvelope and btkMsgPeer members of asyncoremt.dll that read only their own fields.

enum BtkErrorT {};
class btkMsgPeer;
class btkCommEndpoint;

class btkMsgEnvelope {
public:
    virtual bool CreateReply(btkMsgEnvelope**) const;
    virtual unsigned __int64 GetSequence() const;
    virtual unsigned __int64 GetReplyOnSequence() const;
    short GetMsgVersion() const;
    void SetMsgVersion(short version);
    const void* AccessData(unsigned __int64* size) const;
    btkMsgPeer const* GetFrom() const;
    btkMsgPeer const* GetTo() const;
private:
    char reserved[0x8];
    unsigned short msgVersion;
    char reserved2[0x6];
    const void* payload;
    int payloadSize;
    char reserved3[0x4];
    btkMsgPeer* from;
    btkMsgPeer* to;
};

bool btkMsgEnvelope::CreateReply(btkMsgEnvelope**) const
{
    return false;
}

unsigned __int64 btkMsgEnvelope::GetSequence() const
{
    return 0;
}

unsigned __int64 btkMsgEnvelope::GetReplyOnSequence() const
{
    return 0;
}

short btkMsgEnvelope::GetMsgVersion() const
{
    return msgVersion;
}

void btkMsgEnvelope::SetMsgVersion(short version)
{
    msgVersion = version;
}

const void* btkMsgEnvelope::AccessData(unsigned __int64* size) const
{
    if (size) {
        *size = payloadSize;
    }
    return payload;
}

btkMsgPeer const* btkMsgEnvelope::GetFrom() const
{
    return from;
}

btkMsgPeer const* btkMsgEnvelope::GetTo() const
{
    return to;
}

class btkMsgPeer {
public:
    virtual BtkErrorT StripNonAccessibleEndpoints(btkMsgPeer const*);
    unsigned int CountEndpoints() const;
    btkCommEndpoint const* GetEndpoint(unsigned int index) const;
private:
    char reserved[0x20];
    btkCommEndpoint** endpoints;
    unsigned int endpointCount;
};

unsigned int btkMsgPeer::CountEndpoints() const
{
    return endpointCount;
}

btkCommEndpoint const* btkMsgPeer::GetEndpoint(unsigned int index) const
{
    return index < endpointCount ? endpoints[index] : nullptr;
}

BtkErrorT btkMsgPeer::StripNonAccessibleEndpoints(btkMsgPeer const* other)
{
    if (other) {
        return static_cast<BtkErrorT>(0);
    }
    return static_cast<BtkErrorT>(0x23);
}
