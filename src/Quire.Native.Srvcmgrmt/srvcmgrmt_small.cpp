// Small accessors, flag setters and constant-returning overrides of srvcmgrmt.dll. Each class declares only the
// members this file uses; the offsets are the original's (a polymorphic class has its vtable pointer at +0x0).

#include <cstdint>

enum BtkErrorT {};

class btkMsgPeer;
class btkOStream;
class btkMsgEnvelope;
struct SvcMsgPairClientProxyT;

class btkSvcRecoveryConnector {
    char reserved[0x10];
    bool recoveryEnabled;

public:
    void DisableRecovery();
};

class btkSvcProxyImplBase {
public:
    virtual const btkMsgPeer* GetClientPeer() const;

protected:
    BtkErrorT EnableServiceRecovery();
    BtkErrorT EnableServiceStatusChannel();

private:
    char reserved[0x8];
    unsigned int flags;
    char pad[4];
    const btkMsgPeer* clientPeer;
};

class btkSvcConnector {
public:
    unsigned long GetSvcProcessID() const;
    unsigned long long GetSvcStartTime() const;

protected:
    virtual bool OnQueueCallbackInfo();

private:
    char reserved[0xB0];
    unsigned long svcProcessID;
    char pad[4];
    unsigned long long svcStartTime;
};

class btkSvcContainerMsgSessionBase {
protected:
    virtual BtkErrorT OnMsgPairClientProxy(btkMsgEnvelope*, SvcMsgPairClientProxyT*);
};

class btkSvcPsMsgSessionBase {
private:
    virtual bool OnRegisterSessionFailed(bool);
};

class SvcMsgWorkerStoppingT {
public:
    virtual BtkErrorT WriteTo(btkOStream*, short);
};

struct SvcMsgShutdownT {
    char reserved[8];
    bool flag;

public:
    SvcMsgShutdownT& operator=(const SvcMsgShutdownT& other);
};

struct SvcMsgWorkStartedPayload {
    std::uint64_t low;
    std::uint64_t high;
};

struct SvcMsgWorkStartedT {
    char reserved[8];
    SvcMsgWorkStartedPayload payload;

public:
    SvcMsgWorkStartedT& operator=(const SvcMsgWorkStartedT& other);
};

struct SvcInitExtDataPayload {
    std::uint64_t low;
    std::uint64_t high;
};

struct SvcInitExtDataT {
    SvcInitExtDataPayload payload;

public:
    SvcInitExtDataT& operator=(const SvcInitExtDataT& other);
};

struct btkXDRSerializable {
public:
    btkXDRSerializable& operator=(const btkXDRSerializable& other);
};

void btkSvcRecoveryConnector::DisableRecovery() { recoveryEnabled = false; }

const btkMsgPeer* btkSvcProxyImplBase::GetClientPeer() const { return clientPeer; }

BtkErrorT btkSvcProxyImplBase::EnableServiceRecovery()
{
    flags |= 1;
    return static_cast<BtkErrorT>(0);
}

BtkErrorT btkSvcProxyImplBase::EnableServiceStatusChannel()
{
    flags |= 2;
    return static_cast<BtkErrorT>(0);
}

unsigned long btkSvcConnector::GetSvcProcessID() const { return svcProcessID; }

unsigned long long btkSvcConnector::GetSvcStartTime() const { return svcStartTime; }

bool btkSvcConnector::OnQueueCallbackInfo() { return true; }

BtkErrorT btkSvcContainerMsgSessionBase::OnMsgPairClientProxy(btkMsgEnvelope*, SvcMsgPairClientProxyT*)
{
    return static_cast<BtkErrorT>(1);
}

bool btkSvcPsMsgSessionBase::OnRegisterSessionFailed(bool) { return false; }

BtkErrorT SvcMsgWorkerStoppingT::WriteTo(btkOStream*, short) { return static_cast<BtkErrorT>(0); }

SvcMsgShutdownT& SvcMsgShutdownT::operator=(const SvcMsgShutdownT& other)
{
    flag = other.flag;
    return *this;
}

SvcMsgWorkStartedT& SvcMsgWorkStartedT::operator=(const SvcMsgWorkStartedT& other)
{
    payload = other.payload;
    return *this;
}

SvcInitExtDataT& SvcInitExtDataT::operator=(const SvcInitExtDataT& other)
{
    payload = other.payload;
    return *this;
}

btkXDRSerializable& btkXDRSerializable::operator=(const btkXDRSerializable&) { return *this; }
