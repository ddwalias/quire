// btkSvcClntSessionRegistry, btkSvcSession and btkSvcIdleStateMonitor members of dlmmgrmt.dll that read no other code.

struct UniIdT {
    char bytes[16];
};

class btkSvcSession {
public:
    struct OpaqueClientSession;
    virtual bool IsRecoveredAfterCrash() const;
};

bool btkSvcSession::IsRecoveredAfterCrash() const
{
    return false;
}

class btkSvcIdleStateMonitor {
public:
    btkSvcIdleStateMonitor& operator=(btkSvcIdleStateMonitor const&);
    bool IsQuitting() const;
    void SetIdleTimeout(int timeout);
protected:
    virtual void QuitService();
private:
    void* field8;
    void* field10;
    void* field18;
    void* field20;
    void* field28;
    int idleTimeout;
    int field34;
    bool field38;
    bool field39;
    bool quitting;
};

btkSvcIdleStateMonitor& btkSvcIdleStateMonitor::operator=(btkSvcIdleStateMonitor const&) = default;

void btkSvcIdleStateMonitor::SetIdleTimeout(int timeout)
{
    if (timeout == -1) {
        idleTimeout = timeout;
        return;
    }
    if (timeout >= 0) {
        idleTimeout = timeout;
    }
}

bool btkSvcIdleStateMonitor::IsQuitting() const
{
    return quitting;
}

class btkSvcClntSessionRegistry {
public:
    class ChannelSession {
    public:
        virtual ~ChannelSession();
    };

    class ManagedOpaqueSession {
    public:
        virtual bool IsAuxSession() const;
        virtual bool IsSelfConnected() const;
        virtual bool IsServiceConnected(UniIdT&) const;
        virtual const char* GetOwner() const;
        virtual UniIdT GetID() const;
        const char* GetURI() const;
        btkSvcSession::OpaqueClientSession* GetSession() const;
    private:
        char reserved[0x10];
        btkSvcSession::OpaqueClientSession* session;
        const char* owner;
        UniIdT id;
    };
};

bool btkSvcClntSessionRegistry::ManagedOpaqueSession::IsAuxSession() const
{
    return false;
}

bool btkSvcClntSessionRegistry::ManagedOpaqueSession::IsSelfConnected() const
{
    return false;
}

bool btkSvcClntSessionRegistry::ManagedOpaqueSession::IsServiceConnected(UniIdT&) const
{
    return false;
}

const char* btkSvcClntSessionRegistry::ManagedOpaqueSession::GetOwner() const
{
    return owner;
}

UniIdT btkSvcClntSessionRegistry::ManagedOpaqueSession::GetID() const
{
    return id;
}

const char* btkSvcClntSessionRegistry::ManagedOpaqueSession::GetURI() const
{
    return owner;
}

btkSvcSession::OpaqueClientSession* btkSvcClntSessionRegistry::ManagedOpaqueSession::GetSession() const
{
    return session;
}
