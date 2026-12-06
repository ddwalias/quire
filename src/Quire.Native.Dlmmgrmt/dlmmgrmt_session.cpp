// btkSvcClntSessionRegistry, btkSvcSession and btkSvcIdleStateMonitor members of dlmmgrmt.dll that read no other code.

struct UniIdT;

class btkSvcSession {
public:
    virtual bool IsRecoveredAfterCrash() const;
};

bool btkSvcSession::IsRecoveredAfterCrash() const
{
    return false;
}

class btkSvcIdleStateMonitor {
public:
    bool IsQuitting() const;
protected:
    virtual void QuitService();
private:
    char reserved[0x28];
    int idleTimeout;
    char reserved2[0x6];
    bool quitting;
};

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
        const char* GetURI() const;
    private:
        char reserved[0x18];
        const char* owner;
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

const char* btkSvcClntSessionRegistry::ManagedOpaqueSession::GetURI() const
{
    return owner;
}
