// LuProcessNames members of lutilsmt.dll that read or update only their own fields.

class btkString {
    void* handle;
};

class LuProcessNames {
public:
    void FlushNum(int count);
    btkString& GetName(int index) const;
private:
    char reserved[0x8];
    btkString* names;
    char reserved2[0x30];
    int flushNum;
};

btkString& LuProcessNames::GetName(int index) const
{
    return names[static_cast<unsigned int>(index)];
}
