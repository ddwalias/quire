// LuInterface_AppRegistry assignment operators of lutilsmt.dll: they copy the two interface words.

class LuInterface_AppRegistry {
public:
    virtual ~LuInterface_AppRegistry();
    LuInterface_AppRegistry& operator=(LuInterface_AppRegistry const&);
    LuInterface_AppRegistry& operator=(LuInterface_AppRegistry&&);
private:
    void* field8;
    void* field10;
};

LuInterface_AppRegistry& LuInterface_AppRegistry::operator=(LuInterface_AppRegistry const&) = default;

LuInterface_AppRegistry& LuInterface_AppRegistry::operator=(LuInterface_AppRegistry&&) = default;
