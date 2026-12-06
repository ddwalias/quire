// LuPeer2Peer and LuPeer2PeerSession members of lutilsmt.dll that read no other code of the DLL.

#include <Windows.h>

class btkMsgEnvelope;

class LuPeer2Peer {
public:
    virtual bool IsCommEvHandlerRestricted() const;
private:
    bool IsSafeToDestroy() const;
    char reserved[0x4C];
    int pendingConnects;
    char reserved2[0x24];
    int pendingSends;
    int pendingSessions;
};

bool LuPeer2Peer::IsSafeToDestroy() const
{
    return pendingSessions == 0 && pendingSends == 0 && pendingConnects == 0;
}

bool LuPeer2Peer::IsCommEvHandlerRestricted() const
{
    return false;
}

class LuPeer2PeerSession {
public:
    virtual ~LuPeer2PeerSession();
    virtual bool delayProcessing(btkMsgEnvelope*) const;
protected:
    virtual bool IsCommEvHandlerRestricted() const;
    bool IsInitialized() const;
private:
    char reserved[0x18];
    void* session;
};

bool LuPeer2PeerSession::delayProcessing(btkMsgEnvelope*) const
{
    return false;
}

bool LuPeer2PeerSession::IsCommEvHandlerRestricted() const
{
    return false;
}

bool LuPeer2PeerSession::IsInitialized() const
{
    return session != nullptr;
}
