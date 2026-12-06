// LuInterface<AppDataRegistry> and AppDataRegistry members of lutilsmt.dll that read no other code of the DLL.

#include <Windows.h>

enum BtkErrorT {};
class AppDataRegistry;
class AppDataPropertyRecord;
class btkEvHandler;
class btkEvProcessor;

template<class T> class LuInterface;

template<> class LuInterface<AppDataRegistry> {
public:
    virtual ~LuInterface();
    LuInterface& operator=(LuInterface const&);
    AppDataRegistry* GetInterface();
    virtual btkEvProcessor* getEvProcessor();
private:
    void* field8;
    AppDataRegistry* interfaceObject;
};

LuInterface<AppDataRegistry>& LuInterface<AppDataRegistry>::operator=(LuInterface const&) = default;

AppDataRegistry* LuInterface<AppDataRegistry>::GetInterface()
{
    return interfaceObject;
}

btkEvProcessor* LuInterface<AppDataRegistry>::getEvProcessor()
{
    return nullptr;
}

class AppDataRegistry {
public:
    virtual ~AppDataRegistry();
    virtual BtkErrorT Query(AppDataPropertyRecord&, btkEvHandler*);
    virtual BtkErrorT QueryData(AppDataPropertyRecord&, btkEvHandler*);
};

BtkErrorT AppDataRegistry::Query(AppDataPropertyRecord&, btkEvHandler*)
{
    return static_cast<BtkErrorT>(0x20);
}

BtkErrorT AppDataRegistry::QueryData(AppDataPropertyRecord&, btkEvHandler*)
{
    return static_cast<BtkErrorT>(0x20);
}
