// LuInterface_AppRegistry assignment operators of lutilsmt.dll: they copy the two interface words.

enum BtkErrorT {};
class btkString;

class LuInterface_AppRegistry {
public:
    virtual ~LuInterface_AppRegistry();
    LuInterface_AppRegistry& operator=(LuInterface_AppRegistry const&);
    LuInterface_AppRegistry& operator=(LuInterface_AppRegistry&&);
protected:
    virtual void OnAppRegistryApplAdded(BtkErrorT, btkString*);
private:
    void* field8;
    void* field10;
};

void LuInterface_AppRegistry::OnAppRegistryApplAdded(BtkErrorT, btkString*)
{
}

LuInterface_AppRegistry& LuInterface_AppRegistry::operator=(LuInterface_AppRegistry const&) = default;

LuInterface_AppRegistry& LuInterface_AppRegistry::operator=(LuInterface_AppRegistry&&) = default;
