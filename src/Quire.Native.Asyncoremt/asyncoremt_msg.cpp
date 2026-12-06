// btkMsgEnvelope and btkMsgPeer members of asyncoremt.dll that read only their own fields.

class btkMsgPeer;

class btkMsgEnvelope {
public:
    virtual bool CreateReply(btkMsgEnvelope**) const;
    short GetMsgVersion() const;
    void SetMsgVersion(short version);
    btkMsgPeer const* GetFrom() const;
    btkMsgPeer const* GetTo() const;
private:
    char reserved[0x8];
    unsigned short msgVersion;
    char reserved2[0x16];
    btkMsgPeer* from;
    btkMsgPeer* to;
};

bool btkMsgEnvelope::CreateReply(btkMsgEnvelope**) const
{
    return false;
}

short btkMsgEnvelope::GetMsgVersion() const
{
    return msgVersion;
}

void btkMsgEnvelope::SetMsgVersion(short version)
{
    msgVersion = version;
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
    unsigned int CountEndpoints() const;
private:
    char reserved[0x30];
    unsigned int endpointCount;
};

unsigned int btkMsgPeer::CountEndpoints() const
{
    return endpointCount;
}
