// Thread, thread group, message and message transport members of asyncoremt.dll that return fixed results.

enum BtkErrorT {};
enum PriorityT {};
class btkOStream;
class btkURI;
class btkMsgTransport;

class btkThread {
public:
    BtkErrorT BindToProcessor(unsigned int processor);
    BtkErrorT SetPriority(PriorityT priority);
};

BtkErrorT btkThread::BindToProcessor(unsigned int)
{
    return static_cast<BtkErrorT>(0);
}

BtkErrorT btkThread::SetPriority(PriorityT)
{
    return static_cast<BtkErrorT>(0);
}

class btkThrFactory {
public:
    static BtkErrorT ShutdownAll();
};

BtkErrorT btkThrFactory::ShutdownAll()
{
    return static_cast<BtkErrorT>(0);
}

class btkThrGroup {
public:
    virtual BtkErrorT Cancel();
private:
    virtual BtkErrorT DoShutdown();
};

BtkErrorT btkThrGroup::DoShutdown()
{
    return static_cast<BtkErrorT>(0x20);
}

class btkMessage {
public:
    BtkErrorT CreateBodyStream(btkOStream**);
    BtkErrorT SetLinkToBody(btkURI const&);
};

BtkErrorT btkMessage::CreateBodyStream(btkOStream**)
{
    return static_cast<BtkErrorT>(0x20);
}

BtkErrorT btkMessage::SetLinkToBody(btkURI const&)
{
    return static_cast<BtkErrorT>(0x20);
}

class btkMsgTransport {
public:
    static BtkErrorT RegisterNew(btkMsgTransport*, unsigned int*);
    static btkMsgTransport* UnRegister(unsigned int);
};

BtkErrorT btkMsgTransport::RegisterNew(btkMsgTransport*, unsigned int*)
{
    return static_cast<BtkErrorT>(0x20);
}

btkMsgTransport* btkMsgTransport::UnRegister(unsigned int)
{
    return nullptr;
}
