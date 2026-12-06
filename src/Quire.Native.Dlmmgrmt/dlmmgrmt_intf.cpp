// btkInterface and btkIntfFactory members of dlmmgrmt.dll that read no other code of the DLL.

struct IntfFactoryEntryT {
    char reserved[0x90];
    unsigned short implLevel;
    unsigned short minCompatLevel;
};

class btkInterface {
public:
    void SetFactoryInfo(IntfFactoryEntryT* info);
    virtual short GetImplLevel() const;
    virtual short GetMinCompatLevel() const;
protected:
    virtual void ReportFinished();
private:
    bool operator==(btkInterface const&);
    char reserved[0x8];
    IntfFactoryEntryT* factoryInfo;
};

short btkInterface::GetImplLevel() const
{
    IntfFactoryEntryT* entry = reinterpret_cast<IntfFactoryEntryT*>(reinterpret_cast<unsigned __int64>(factoryInfo) & ~static_cast<unsigned __int64>(7));
    if (!entry) {
        return static_cast<short>(-1);
    }
    return static_cast<short>(entry->implLevel);
}

short btkInterface::GetMinCompatLevel() const
{
    IntfFactoryEntryT* entry = reinterpret_cast<IntfFactoryEntryT*>(reinterpret_cast<unsigned __int64>(factoryInfo) & ~static_cast<unsigned __int64>(7));
    if (!entry) {
        return static_cast<short>(-1);
    }
    return static_cast<short>(entry->minCompatLevel);
}

void btkInterface::SetFactoryInfo(IntfFactoryEntryT* info)
{
    if (factoryInfo == nullptr) {
        factoryInfo = info;
    }
}

bool btkInterface::operator==(btkInterface const&)
{
    return false;
}

class btkIntfFactory {
private:
    bool operator==(btkIntfFactory const&);
};

bool btkIntfFactory::operator==(btkIntfFactory const&)
{
    return false;
}
